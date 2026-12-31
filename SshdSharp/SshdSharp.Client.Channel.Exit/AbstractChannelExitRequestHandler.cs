/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements. See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership. The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License. You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied. See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */
namespace SshdSharp.Client.Channel.Exit;

using Sharpen;
using AbstractChannelRequestHandler = SshdSharp.Common.Channel.AbstractChannelRequestHandler;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using IChannel = SshdSharp.Common.Channel.IChannel;
using INamedResource = SshdSharp.Common.INamedResource;

/// <summary>
/// Provides a common base class for channel request handlers that deal with various &quot;<c>exit-XXX</c>&quot;
/// requests. Once such a request has been successfully processed, an <see cref="global::SshdSharp.Common.Util.IEventNotifier{E}"/> can be invoked indicating the
/// processed event.
/// </summary>
/// <typeparam name="V">Type of data being extracted from the request when processed</typeparam>
public abstract class AbstractChannelExitRequestHandler<V> : AbstractChannelRequestHandler, INamedResource {
	protected internal readonly AtomicReference<V> holder;

	protected internal readonly global::SshdSharp.Common.Util.IEventNotifier<string> notifier;

	/// <param name="holder">An <c>AtomicReference</c> that will hold the extracted request data</param>
	/// <param name="notifier">
	/// An <see cref="global::SshdSharp.Common.Util.IEventNotifier{E}"/> to be invoked when request is successfully processed and the holder has
	///                 been updated with the processed request data
	/// </param>
	protected internal AbstractChannelExitRequestHandler(AtomicReference<V> holder, global::SshdSharp.Common.Util.IEventNotifier<string> notifier) {
		this.holder = Objects.RequireNonNull<AtomicReference<V>>(holder, "No exit status holder");
		this.notifier = Objects.RequireNonNull<global::SshdSharp.Common.Util.IEventNotifier<string>>(notifier, "No event notifier");
	}

	// see RFC4254 section 6.10
	public override global::SshdSharp.Common.Channel.IRequestHandler.Result Process(IChannel channel, string request, bool wantReply, Buffer buffer) {
		string name = Name;
		if (name.Equals(request)) {
			V value = ProcessRequestValue(channel, request, buffer);
			if (value != null) {
				if (log.IsDebugEnabled()) {
					log.Debug("process({})[{}] wantReply={}: {}", channel, request, wantReply, value);
				}
				holder.Set(value);
				NotifyStateChanged(channel, request, value);
				return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess;
			}
		}
		if (log.IsTraceEnabled()) {
			log.Trace("process({}) wantReply={} ignore request={}", channel, wantReply, request);
		}
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.Unsupported;
	}

	/// <summary>
	/// Invoked by default from <see cref="AbstractChannelExitRequestHandler{V}.Process"/> when a request matching the handler's
	/// name is received
	/// </summary>
	/// <param name="channel">The <see cref="IChannel"/> through which the request was received</param>
	/// <param name="request">
	/// The received request - Note: guaranteed to match the handler's name if invoked from
	///                   <see cref="AbstractChannelExitRequestHandler{V}.Process"/>
	/// </param>
	/// <param name="buffer">The received <see cref="Buffer"/> for extracting the data</param>
	/// <returns>
	/// The extracted data - if <c>null</c> then request is ignored and <c>Unsupported</c> is
	///                   returned
	/// </returns>
	/// <exception cref="System.Exception">If failed to process the received request buffer</exception>
	protected internal abstract V ProcessRequestValue(IChannel channel, string request, Buffer buffer);

	/// <summary>
	/// Notifies that some change has been made to the data in the holder. The reported event is obtained via the
	/// <see cref="AbstractChannelExitRequestHandler{V}.GetEvent"/> call
	/// </summary>
	/// <param name="channel">The <see cref="IChannel"/> through which the request was received</param>
	/// <param name="request">The processed request</param>
	/// <param name="value">The processed value</param>
	protected internal virtual void NotifyStateChanged(IChannel channel, string request, V value) {
		string @event = GetEvent(channel, request, value);
		try {
			notifier.NotifyEvent(@event);
			if (log.IsDebugEnabled()) {
				log.Debug("notifyStateChanged({})[{}] event={}", channel, request, @event);
			}
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			Warn("notifyStateChanged({})[{}] Failed ({}) to notify event={}: {}", channel, request, e.GetType().GetSimpleName(), @event, e.Message, e);
			if (Sharpen.Throwables.IsRuntime(e)) {
				throw (System.Exception)e;
			}
			throw new System.ArgumentException(Throwables.TextOf(e), e);
		}
	}

	/// <param name="channel">The <see cref="IChannel"/> through which the request was received</param>
	/// <param name="request">The processed request</param>
	/// <param name="value">The processed value</param>
	/// <returns>The event name to be used - default: <see cref="INamedResource.Name"/> value</returns>
	protected internal virtual string GetEvent(IChannel channel, string request, V value) {
		return Name;
	}

	public abstract string Name { get; }
}
